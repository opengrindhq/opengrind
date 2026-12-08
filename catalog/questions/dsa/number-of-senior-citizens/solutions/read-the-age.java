class Solution {
    public int countSeniors(String[] details) {
        int count = 0;
        for (String d : details) {
            // Positions 11 and 12 hold the two-digit age.
            int age = Integer.parseInt(d.substring(11, 13));
            if (age > 60) count++;
        }
        return count;
    }
}
