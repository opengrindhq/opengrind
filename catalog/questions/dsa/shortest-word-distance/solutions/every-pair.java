import java.util.ArrayList;
import java.util.List;

class Solution {
    public int shortestDistance(String[] words, String word1, String word2) {
        List<Integer> places1 = new ArrayList<>(), places2 = new ArrayList<>();
        for (int i = 0; i < words.length; i++) {
            if (words[i].equals(word1)) places1.add(i);
            if (words[i].equals(word2)) places2.add(i);
        }
        int best = words.length;
        for (int place1 : places1) {
            for (int place2 : places2) {
                int first = Math.min(place1, place2), second = Math.max(place1, place2);
                int gap = second - first;
                best = Math.min(best, gap);
            }
        }
        return best;
    }
}
