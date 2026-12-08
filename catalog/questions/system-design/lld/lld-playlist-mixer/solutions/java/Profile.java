import java.util.List;

/** What one user does not want to hear, as three lists and the chain made of them. */
class Profile {
    final Blocklist genres = new Blocklist(song -> song.genre);
    final Blocklist languages = new Blocklist(song -> song.language);
    final Blocklist muted = new Blocklist(song -> song.id);
    final Filter filter = new FilterChain(List.of(genres, languages, muted));
}
