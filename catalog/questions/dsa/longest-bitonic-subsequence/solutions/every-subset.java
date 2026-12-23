import java.util.ArrayList;
import java.util.List;

class Solution {
    public int longestBitonicSubsequence(int[] arr) {
        int n = arr.length;
        int best = 0;
        // Each bit of mask says whether that element is kept.
        for (long mask = 1; mask < (1L << n); mask++) {
            List<Integer> seq = new ArrayList<>();
            for (int i = 0; i < n; i++)
                if ((mask >> i & 1) == 1) seq.add(arr[i]);
            int k = 0;
            while (k + 1 < seq.size() && seq.get(k) < seq.get(k + 1)) k++; // climb as far as it rises
            while (k + 1 < seq.size() && seq.get(k) > seq.get(k + 1)) k++; // then go down as far as it falls
            if (k == seq.size() - 1) best = Math.max(best, seq.size());
        }
        return best;
    }
}
