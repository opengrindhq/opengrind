import java.util.ArrayList;
import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Owns the two song lists, the proportion and every user's profile. */
class Studio {
    private final Map<String, ListSource> sources = new LinkedHashMap<>();
    private final Map<String, Profile> profiles = new HashMap<>();
    private final Mixer mixer = new Mixer();
    private final Filter everyone = new AllowAll();
    private Ratio ratio = new Ratio(1, 1);

    Studio() {
        sources.put("curated", new ListSource());
        sources.put("recommended", new ListSource());
    }

    boolean addSong(String source, String song, String genre, String language) {
        ListSource target = sources.get(source);
        return target != null && target.add(new Song(song, genre, language));
    }

    boolean setMix(int curated, int recommended) {
        if (curated < 1 || curated > 100 || recommended < 1 || recommended > 100) {
            return false;
        }
        ratio = new Ratio(curated, recommended);
        return true;
    }

    List<String> playlist(int count) {
        return mix(everyone, count);
    }

    List<String> playlistFor(String user, int count) {
        if (user.isEmpty()) {
            return new ArrayList<>();
        }
        Profile profile = profiles.get(user);
        return mix(profile == null ? everyone : profile.filter, count);
    }

    boolean blockGenre(String user, String genre) {
        return !user.isEmpty() && profileOf(user).genres.add(genre);
    }

    boolean blockLanguage(String user, String language) {
        return !user.isEmpty() && profileOf(user).languages.add(language);
    }

    boolean muteSong(String user, String song) {
        return !user.isEmpty() && profileOf(user).muted.add(song);
    }

    private Profile profileOf(String user) {
        return profiles.computeIfAbsent(user, name -> new Profile());
    }

    private List<String> mix(Filter rule, int count) {
        return mixer.mix(sources.get("curated"), sources.get("recommended"), ratio, rule, count);
    }
}
