class Solution {
    public String finalDirection(String moves) {
        String names = "NESW";
        int net = 0;
        for (char turn : moves.toCharArray()) {
            if (turn == 'R') {
                net += 1;
            } else {
                net -= 1;
            }
        }
        // % keeps the sign of net here, so add 4 before the last %.
        int place = ((net % 4) + 4) % 4;
        return String.valueOf(names.charAt(place));
    }
}
