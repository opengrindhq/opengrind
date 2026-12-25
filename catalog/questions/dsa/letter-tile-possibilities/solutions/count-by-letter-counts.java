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

        // Each choice takes some tiles of every letter. Those tiles lay out in length! / (c1! c2! ...) rows.
        long total = 0;
        int[] choice = new int[counts.size()];
        while (true) {
            int length = 0;
            for (int c : choice) length += c;
            if (length > 0) {
                long orders = fact[length];
                long arrangements = orders;
                for (int c : choice) arrangements /= fact[c];  // c equal tiles swap in c! ways without changing the row
                total += arrangements;
            }
            // Move to the next choice, like counting in a mixed-radix number.
            int k = 0;
            while (k < choice.length && choice[k] == counts.get(k)) {
                choice[k] = 0;
                k++;
            }
            if (k == choice.length) break;
            choice[k]++;
        }
        return (int) total;
    }
}
