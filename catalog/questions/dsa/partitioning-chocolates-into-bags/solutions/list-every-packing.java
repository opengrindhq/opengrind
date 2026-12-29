import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countPartitions(int n, int k) {
        int MOD = 1000000007;
        List<List<String>> packings = new ArrayList<>(); // each packing is a list of bags
        packings.add(new ArrayList<>());
        int count = 0;
        for (int i = 1; i <= n; i++) {
            List<List<String>> grown = new ArrayList<>();
            int left = n - i; // chocolates still to come
            for (List<String> packing : packings) {
                int bags = packing.size();
                int missing = k - bags;
                if (missing <= left) { // the chocolates still to come can open the missing bags
                    for (int b = 0; b < bags; b++) {
                        List<String> joined = new ArrayList<>(packing);
                        joined.set(b, joined.get(b) + " " + i);
                        grown.add(joined);
                    }
                }
                if (missing > 0) {
                    List<String> opened = new ArrayList<>(packing);
                    opened.add(String.valueOf(i));
                    grown.add(opened);
                }
                count = grown.size();
            }
            packings = grown;
        }
        return count % MOD;
    }
}
