import java.util.List;

/** Anything that can list its songs in the order they should be tried. */
interface SongSource {
    List<Song> songs();
}
