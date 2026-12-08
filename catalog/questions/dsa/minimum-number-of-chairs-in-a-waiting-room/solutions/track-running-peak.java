class Solution {
    public int minimumChairs(String s) {
        int occupied = 0, most = 0;
        for (char event : s.toCharArray()) {
            if (event == 'E') {
                occupied++;
                most = Math.max(most, occupied);
            } else {
                occupied--;
            }
        }
        return most;
    }
}
