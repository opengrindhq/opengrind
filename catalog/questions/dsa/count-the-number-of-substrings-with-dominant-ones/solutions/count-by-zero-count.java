class Solution {
    public int numberOfSubstrings(String s) {
        int n = s.length();
        int[] zerosAt = new int[n + 1];
        int m = 0;
        for (int i = 0; i < n; i++) {
            if (s.charAt(i) == '0') zerosAt[m++] = i;
        }
        zerosAt[m] = n;  // sentinel, so the zero after the last one is always there
        int total = 0;
        int k = 0;  // index in zerosAt of the first zero at or after the start
        for (int start = 0; start < n; start++) {
            int room = n - start;  // characters from the start to the end of s
            for (int z = 0; k + z <= m; z++) {
                int reach = z == 0 ? start : zerosAt[k + z - 1];  // first end that gives z zeros
                int shortest = z + z * z;  // z zeros, and the z * z ones they need
                int enough = start + shortest - 1;  // first end that makes it long enough
                int first = Math.max(reach, enough);
                if (shortest > room) break;  // more zeros need an even longer substring
                int last = zerosAt[k + z] - 1;  // the next zero ends this group
                int found = Math.max(0, last - first + 1);
                total += found;
            }
            if (s.charAt(start) == '0') k++;
        }
        return total;
    }
}
