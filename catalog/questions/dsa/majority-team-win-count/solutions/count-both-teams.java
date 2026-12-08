class Solution {
    public char winningTeam(char[] outcomes) {
        int winsA = 0, winsB = 0;
        for (char outcome : outcomes) {
            if (outcome == 'A') winsA++;
            else winsB++;
        }
        return winsA > winsB ? 'A' : 'B';
    }
}
