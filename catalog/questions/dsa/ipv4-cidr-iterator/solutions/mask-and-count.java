class CidrIterator {
    private long cur;
    private long end;  // can be 2^32, so an int is not enough

    public CidrIterator(String block) {
        int slash = block.indexOf('/');
        long base = 0;
        long octet = 0;
        for (int i = 0; i < slash; i++) {
            char ch = block.charAt(i);
            if (ch == '.') {
                base = base * 256 + octet;  // each octet is the next 8 bits
                octet = 0;
            } else {
                octet = octet * 10 + (ch - '0');
            }
        }
        base = base * 256 + octet;
        int hostBits = 32 - Integer.parseInt(block.substring(slash + 1));
        long size = 1L << hostBits;
        long mask = (1L << 32) - size;  // a 1 for each fixed bit, then a 0 for each host bit
        long first = base & mask;  // every host bit is now 0
        cur = first;
        end = first + size;  // one past the last address
    }

    public boolean hasNext() {
        return cur < end;
    }

    public String next() {
        long address = cur++;
        return (address >> 24) + "." + (address >> 16 & 255) + "." + (address >> 8 & 255) + "." + (address & 255);
    }
}
