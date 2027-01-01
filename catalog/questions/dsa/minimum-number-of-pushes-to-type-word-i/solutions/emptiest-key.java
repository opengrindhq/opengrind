class Solution {
    public int minimumPushes(String word) {
        int[] loads = new int[8];
        int total = 0;
        for (int i = 0; i < word.length(); i++) {
            char ch = word.charAt(i);
            // Find the key with the fewest letters. On a tie, keep the first one.
            int key = 0;
            for (int k = 1; k < 8; k++) {
                if (loads[k] < loads[key]) {
                    key = k;
                }
            }
            loads[key]++;
            // The letter goes last on its key, so its place is the number of letters there now.
            int pushes = loads[key];
            total += pushes;
        }
        return total;
    }
}
