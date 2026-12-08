class Solution {
    public int numTilePossibilities(String tiles) {
        int[] count = new int[26];
        for (char c : tiles.toCharArray()) count[c - 'A']++;
        List<Integer> counts = new ArrayList<>();
        for (int c : count) {
            if (c > 0) counts.add(c);
        }

        long[] fact = new long[8];
        fact[0] = 1;
        for (int i = 1; i <= 7; i++) fact[i] = fact[i - 1] * i;

        // Each pick takes some tiles of every letter. Those tiles lay out in length! / (c1! c2! ...) rows.
        long total = 0;
        int[] pick = new int[counts.size()];
        while (true) {
            int length = 0;
            for (int p : pick) length += p;
            if (length > 0) {
                long arrangements = fact[length];
                for (int p : pick) arrangements /= fact[p];
                total += arrangements;
            }
            // Move to the next pick, like counting in a mixed-radix number.
            int k = 0;
            while (k < pick.length && pick[k] == counts.get(k)) {
                pick[k] = 0;
                k++;
            }
            if (k == pick.length) break;
            pick[k]++;
        }
        return (int) total;
    }
}
