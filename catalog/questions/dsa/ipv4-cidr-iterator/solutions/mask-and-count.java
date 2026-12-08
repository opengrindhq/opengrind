class CidrIterator {
    private long cur;
    private long end;

    public CidrIterator(String block) {
        int slash = block.indexOf('/');
        long base = 0;
        long val = 0;
        for (int i = 0; i < slash; i++) {
            char ch = block.charAt(i);
            if (ch == '.') {
                base = (base << 8) | val;
                val = 0;
            } else {
                val = val * 10 + (ch - '0');
            }
        }
        base = (base << 8) | val;
        int hostBits = 32 - Integer.parseInt(block.substring(slash + 1));
        cur = base & ~((1L << hostBits) - 1);
        end = cur + (1L << hostBits);
    }

    public boolean hasNext() {
        return cur < end;
    }

    public String next() {
        long v = cur++;
        return (v >> 24 & 255) + "." + (v >> 16 & 255) + "." + (v >> 8 & 255) + "." + (v & 255);
    }
}
