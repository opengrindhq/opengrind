/** Takes a percent off the whole price of a long enough stay. */
class LongStayRule implements PriceRule {
    int minDays = 0;
    int percentOff = 0;

    @Override
    public long adjust(long total, int start, int end, long rate) {
        if (minDays < 1 || end - start < minDays) {
            return total;
        }
        return total * (100 - percentOff) / 100;
    }
}
