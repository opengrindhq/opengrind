class Solution {
    public int findIntegers(int n) {
        int length = 32 - Integer.numberOfLeadingZeros(n);
        // ways.get(k): how many patterns of k bits have no two 1s side by side.
        List<Integer> ways = new ArrayList<>();
        ways.add(1);
        ways.add(2);
        while (ways.size() <= length) {
            int size = ways.size();
            int starts0 = ways.get(size - 1); // a 0, then any shorter pattern
            int starts10 = ways.get(size - 2); // a 1 needs a 0 after it, then any pattern of what is left
            ways.add(starts0 + starts10);
        }
        int total = 0;
        for (int index = 0; index < length; index++) {
            int shift = length - index - 1; // how many bits are below this one
            int bit = (n >> shift) & 1;
            if (bit == 1) {
                // A 0 here makes the number smaller than n, so the bits below are free.
                int added = ways.get(shift);
                total += added;
                // Two 1s in a row: nothing that still matches n can count, n included.
                if (index > 0 && ((n >> (shift + 1)) & 1) == 1) return total;
            }
        }
        total += 1; // every bit matched without a pair of 1s, so n itself counts
        return total;
    }
}
