import java.util.HashSet;
import java.util.Set;
import java.util.function.Function;

/** Refuses songs whose trait, such as genre or id, is on the list. */
class Blocklist implements Filter {
    private final Function<Song, String> trait;
    private final Set<String> blocked = new HashSet<>();

    Blocklist(Function<Song, String> trait) {
        this.trait = trait;
    }

    boolean add(String value) {
        return !value.isEmpty() && blocked.add(value);
    }

    @Override
    public boolean allows(Song song) {
        return !blocked.contains(trait.apply(song));
    }
}
