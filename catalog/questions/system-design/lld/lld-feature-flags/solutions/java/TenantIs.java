/** Meets the requests of one exact tenant. */
class TenantIs implements Condition {
    private final String tenant;

    private TenantIs(String tenant) {
        this.tenant = tenant;
    }

    /** Null if the tenant is empty. */
    static TenantIs of(String tenant) {
        return tenant.isEmpty() ? null : new TenantIs(tenant);
    }

    @Override
    public boolean test(Context context) {
        return tenant.equals(context.tenant);
    }
}
