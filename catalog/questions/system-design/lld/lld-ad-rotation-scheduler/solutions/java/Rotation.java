import java.util.List;

interface Rotation {
    /** The campaign to serve now, or null if none can be shown. */
    Campaign pick(List<Campaign> entries, long now);
}
