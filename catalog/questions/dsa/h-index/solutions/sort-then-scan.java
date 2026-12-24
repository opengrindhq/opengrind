import java.util.Arrays;

class Solution {
    public int hIndex(int[] citations) {
        int n = citations.length;
        int[] ascending = citations.clone();
        Arrays.sort(ascending);
        int[] ranked = new int[n];  // most cited first
        for (int i = 0; i < n; i++) ranked[i] = ascending[n - 1 - i];
        int h = 0;
        for (int position = 1; position <= n; position++) {
            int count = ranked[position - 1];
            if (count >= position) h = position;
        }
        return h;
    }
}
