/** The rule that refuses nothing. */
class AllowAll implements Filter {
    @Override
    public boolean allows(Song song) {
        return true;
    }
}
