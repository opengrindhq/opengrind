class Solution {
    public int furthestDistanceFromOrigin(String moves) {
        int left = 0, right = 0, wildcards = 0;
        for (int i = 0; i < moves.length(); i++) {
            char move = moves.charAt(i);
            if (move == 'L') left++;
            else if (move == 'R') right++;
            else wildcards++;
        }
        int gap = Math.abs(left - right);  // how far from 0 the fixed steps alone finish
        int furthest = gap + wildcards;
        return furthest;
    }
}
