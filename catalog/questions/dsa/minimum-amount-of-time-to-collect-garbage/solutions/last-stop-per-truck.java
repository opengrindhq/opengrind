class Solution {
    public int garbageCollection(String[] garbage, int[] travel) {
        int n = garbage.length;
        int bags = 0;
        // The last house with metal, paper and glass, or -1 if no house has it.
        int[] last = {-1, -1, -1};
        for (int i = 0; i < n; i++) {
            bags += garbage[i].length();
            for (char ch : garbage[i].toCharArray()) {
                int kind = ch == 'M' ? 0 : (ch == 'P' ? 1 : 2);
                last[kind] = i;
            }
        }
        // drive[i] is the number of minutes from house 0 to house i.
        int[] drive = new int[n];
        for (int road = 0; road + 1 < n; road++) drive[road + 1] = drive[road] + travel[road];
        int total = bags;
        for (int stop : last) {
            if (stop >= 0) total += drive[stop];
        }
        return total;
    }
}
