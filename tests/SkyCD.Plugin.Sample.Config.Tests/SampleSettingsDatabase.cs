using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using SkyCD.Plugin.Sample.Config.Models;
using SkyCD.SDK.Collections;
using SkyCD.SDK.Models;
using SkyCD.SDK.Services;

namespace SkyCD.Plugin.Sample.Config.Tests;

internal sealed class SampleSettingsDatabase : IPluginDatabaseService
{
    internal SettingsCollection Settings { get; } = new();

    public IPluginSettingsCollection<TSettings, TId> GetSettingsCollection<TSettings, TId>()
        where TSettings : class, IModel<TId>, new() where TId : notnull =>
        (IPluginSettingsCollection<TSettings, TId>)(object)Settings;

    public IPluginCollection<TRecord, TId> GetCollection<TRecord, TId>(string name)
        where TRecord : class, IModel<TId> where TId : notnull => throw new NotSupportedException();

    public IPluginTemporaryCollection<TRecord, TId> CreateTemporaryCollection<TRecord, TId>(string name)
        where TRecord : class, IModel<TId> where TId : notnull => throw new NotSupportedException();

    internal sealed class SettingsCollection : IPluginSettingsCollection<SampleSettings, string>
    {
        private SampleSettings value = new();
        private IQueryable<SampleSettings> Query => new[] { value }.AsQueryable();
        public event EventHandler<SampleSettings>? Changed;
        public Type ElementType => Query.ElementType;
        public Expression Expression => Query.Expression;
        public IQueryProvider Provider => Query.Provider;
        public bool IsReadOnly => false;
        public SampleSettings Get() => value;
        public void Save(SampleSettings settings)
        {
            if (value == settings) return;
            value = settings;
            Changed?.Invoke(this, value);
        }
        public SampleSettings? FindById(string id) => id == value.Id ? value : null;
        public void Add(SampleSettings item) => Save(item);
        public void Clear() => Save(new SampleSettings());
        public bool Contains(SampleSettings item) => value == item;
        public bool Remove(SampleSettings item)
        {
            if (!Contains(item)) return false;
            Clear();
            return true;
        }
        public IEnumerator<SampleSettings> GetEnumerator() => Query.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
