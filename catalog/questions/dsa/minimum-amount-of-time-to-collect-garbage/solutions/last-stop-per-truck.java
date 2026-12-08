class Solution {
    public int garbageCollection(String[] garbage, int[] travel) {
        int n = garbage.length;
        long total = 0;
        // Last house holding metal, paper and glass, or -1 if none does.
        int[] last = {-1, -1, -1};
        for (int i = 0; i < n; i++) {
            total += garbage[i].length();
            for (char ch : garbage[i].toCharArray()) {
                int kind = ch == 'M' ? 0 : (ch == 'P' ? 1 : 2);
                last[kind] = i;
            }
        }
        // drive[i] is the number of minutes from house 0 to house i.
        long[] drive = new long[n];
        for (int i = 0; i + 1 < n; i++) drive[i + 1] = drive[i] + travel[i];
        for (int kind = 0; kind < 3; kind++) {
            if (last[kind] >= 0) total += drive[last[kind]];
        }
        return (int) total;
    }
}
