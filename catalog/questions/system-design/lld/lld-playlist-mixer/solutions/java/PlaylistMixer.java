import java.util.List;

/** The class the tests call. It only passes calls along to the studio. */
class PlaylistMixer {
    private final Studio studio = new Studio();

    public PlaylistMixer() {
    }

    public boolean addSong(String source, String song, String genre, String language) {
        return studio.addSong(source, song, genre, language);
    }

    public List<String> build(int count) {
        return studio.playlist(count);
    }

    public boolean setMix(int curatedParts, int recommendedParts) {
        return studio.setMix(curatedParts, recommendedParts);
    }

    public boolean blockGenre(String user, String genre) {
        return studio.blockGenre(user, genre);
    }

    public boolean blockLanguage(String user, String language) {
        return studio.blockLanguage(user, language);
    }

    public List<String> buildFor(String user, int count) {
        return studio.playlistFor(user, count);
    }

    public boolean muteSong(String user, String song) {
        return studio.muteSong(user, song);
    }
}
