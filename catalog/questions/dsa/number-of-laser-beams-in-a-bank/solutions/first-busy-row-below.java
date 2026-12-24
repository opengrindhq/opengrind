class Solution {
    public int numberOfBeams(String[] bank) {
        int[] counts = new int[bank.length];
        for (int r = 0; r < bank.length; r++) {
            for (int c = 0; c < bank[r].length(); c++) {
                if (bank[r].charAt(c) == '1') counts[r]++;
            }
        }
        int total = 0;
        for (int i = 0; i < counts.length; i++) {
            int count = counts[i];
            if (count == 0) continue;
            // The first busy row below blocks every beam that would go past it.
            for (int j = i + 1; j < counts.length; j++) {
                if (counts[j] > 0) {
                    int beams = count * counts[j];
                    total += beams;
                    break;
                }
            }
        }
        return total;
    }
}
