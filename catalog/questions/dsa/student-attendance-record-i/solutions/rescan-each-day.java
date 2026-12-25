class Solution {
    public boolean checkRecord(String s) {
        for (int day = 0; day < s.length(); day++) {
            int absences = 0;
            for (int i = 0; i <= day; i++) {
                if (s.charAt(i) == 'A') {
                    absences++;
                }
            }
            if (absences >= 2) {
                return false;
            }
            int windowStart = Math.max(0, day - 2);
            String lastThree = s.substring(windowStart, day + 1);
            if (lastThree.equals("LLL")) {
                return false;
            }
        }
        return true;
    }
}
