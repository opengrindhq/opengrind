import java.util.ArrayList;
import java.util.List;

/** The class the tests call. It only passes calls along and builds the context and conditions each call needs. */
class FeatureFlags {
    private final FlagStore store = new FlagStore();

    public FeatureFlags() {
    }

    public boolean defineFlag(String flag, boolean defaultOn) {
        return store.define(flag, defaultOn);
    }

    public boolean isOn(String flag, String user, String tenant) {
        return store.isOn(flag, Context.of(user, tenant, new ArrayList<>()));
    }

    public boolean addUserRule(String flag, String user, boolean value) {
        return store.addRule(flag, UserIs.of(user), value);
    }

    public boolean addTenantRule(String flag, String tenant, boolean value) {
        return store.addRule(flag, TenantIs.of(tenant), value);
    }

    public boolean clearRules(String flag) {
        return store.clearRules(flag);
    }

    public boolean addPercentRule(String flag, int percent, boolean value) {
        return store.addRule(flag, InRollout.of(flag, percent), value);
    }

    public boolean addAttrRule(String flag, String key, String attrValue, boolean value) {
        return store.addRule(flag, HasAttribute.of(key, attrValue), value);
    }

    public boolean isOnWith(String flag, String user, String tenant, List<String> attrs) {
        return store.isOn(flag, Context.of(user, tenant, attrs));
    }
}
