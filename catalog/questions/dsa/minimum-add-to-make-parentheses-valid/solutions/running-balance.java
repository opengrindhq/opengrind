class Solution {
    public int minAddToMakeValid(String s) {
        int waiting = 0;   // opening brackets still waiting for a closing partner
        int inserted = 0;  // closing brackets that found nothing waiting
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == '(') {
                waiting++;
            } else if (waiting > 0) {
                waiting--;
            } else {
                inserted++;
            }
        }
        return inserted + waiting;
    }
}
