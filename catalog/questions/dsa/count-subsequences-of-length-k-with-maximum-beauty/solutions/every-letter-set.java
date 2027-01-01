import java.util.Arrays;

class Solution {
    public int countKSubsequencesWithMaxBeauty(String s, int k) {
        final long MOD = 1_000_000_007L;
        int[] counted = new int[26];
        for (int i = 0; i < s.length(); i++) counted[s.charAt(i) - 'a']++;
        int[] freq = Arrays.stream(counted).filter(f -> f > 0).toArray();
        int distinct = freq.length;
        if (distinct < k) return 0;
        long best = 0;
        long total = 0;
        // Every way to pick k different letters, starting with the first k.
        int[] picked = new int[k];
        for (int i = 0; i < k; i++) picked[i] = i;
        while (true) {
            long beauty = 0;
            long ways = 1;
            for (int letter : picked) {
                int size = freq[letter];
                beauty += size;
                ways = ways * size % MOD; // this letter can sit at any of its positions
            }
            if (beauty > best) {
                best = beauty;
                total = ways;
            } else if (beauty == best) {
                total = (total + ways) % MOD;
            }
            // The next set: move the last letter that still can move, and restart the ones after it.
            int j = k - 1;
            while (j >= 0 && picked[j] == distinct - k + j) j--;
            if (j < 0) break;
            picked[j]++;
            for (int m = j + 1; m < k; m++) picked[m] = picked[m - 1] + 1;
        }
        return (int) total;
    }
}
