class Solution {
    public boolean checkRecord(String s) {
        int absences = 0;
        int lateRun = 0;
        for (int i = 0; i < s.length(); i++) {
            char day = s.charAt(i);
            if (day == 'A') {
                absences++;
            }
            if (day == 'L') {
                lateRun++;
                if (lateRun >= 3) {
                    return false;
                }
            } else {
                lateRun = 0;
            }
        }
        return absences < 2;
    }
}
