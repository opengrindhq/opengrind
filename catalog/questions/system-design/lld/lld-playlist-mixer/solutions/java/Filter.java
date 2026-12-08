/** One rule about a single song. */
interface Filter {
    boolean allows(Song song);
}
