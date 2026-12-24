class Solution {
    public int numberOfBeams(String[] bank) {
        int total = 0;
        int previous = 0;
        for (String row : bank) {
            int count = 0;
            for (int j = 0; j < row.length(); j++) {
                if (row.charAt(j) == '1') count++;
            }
            if (count == 0) continue;
            int beams = previous * count;
            total += beams;
            previous = count;
        }
        return total;
    }
}
