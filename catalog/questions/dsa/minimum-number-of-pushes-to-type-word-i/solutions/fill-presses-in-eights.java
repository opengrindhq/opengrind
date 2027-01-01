class Solution {
    public int minimumPushes(String word) {
        int total = 0;
        for (int i = 0; i < word.length(); i++) {
            // Every eight letters before this one fill a whole row of places.
            int fullRows = i / 8;
            int pushes = fullRows + 1;
            total += pushes;
        }
        return total;
    }
}
