class Solution {
    public List<String> ipToCidr(String start, long n) {
        long cur = 0;
        for (String part : start.split("\\.")) cur = cur * 256 + Integer.parseInt(part);
        List<String> out = new ArrayList<>();
        while (n > 0) {
            long aligned = cur != 0 ? (cur & -cur) : (1L << 32);
            long size = aligned;
            while (size > n) size /= 2;
            int k = Long.numberOfTrailingZeros(size);
            out.add((cur >> 24) + "." + ((cur >> 16) & 255) + "." + ((cur >> 8) & 255) + "." + (cur & 255) + "/" + (32 - k));
            cur += size;
            n -= size;
        }
        return out;
    }
}
