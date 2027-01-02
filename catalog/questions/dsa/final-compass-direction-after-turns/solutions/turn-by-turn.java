import java.util.Map;

class Solution {
    public String finalDirection(String moves) {
        Map<Character, Character> rightOf = Map.of('N', 'E', 'E', 'S', 'S', 'W', 'W', 'N');
        Map<Character, Character> leftOf = Map.of('N', 'W', 'W', 'S', 'S', 'E', 'E', 'N');
        char heading = 'N';
        for (char turn : moves.toCharArray()) {
            if (turn == 'R') {
                heading = rightOf.get(heading);
            } else {
                heading = leftOf.get(heading);
            }
        }
        return String.valueOf(heading);
    }
}
