import java.util.ArrayList;
import java.util.List;

class Solution {
    public int longestBuiltString(int x, int y, int z) {
        int aa = x, bb = y, ab = z; // pieces left of each kind
        List<String> laid = new ArrayList<>();
        String last = "";
        while (true) {
            String piece = "";
            if (last.equals("AA")) {
                // Only BB can follow AA.
                if (bb > 0) piece = "BB";
            } else if (last.isEmpty() && y > x) {
                // BB can only be first or follow an AA, so a spare BB goes first.
                piece = "BB";
            } else if (ab > 0) {
                piece = "AB";
            } else if (aa > 0) {
                piece = "AA";
            }
            if (piece.isEmpty()) break;
            if (piece.equals("AA")) aa--;
            else if (piece.equals("BB")) bb--;
            else ab--;
            laid.add(piece);
            last = piece;
        }
        return 2 * laid.size();
    }
}
