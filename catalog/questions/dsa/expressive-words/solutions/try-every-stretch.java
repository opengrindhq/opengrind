import java.util.ArrayList;
import java.util.List;

class Solution {
    public int expressiveWords(String s, String[] words) {
        int count = 0;
        for (String word : words) {
            if (reach(s, split(word), "", 0)) {
                count++;
            }
        }
        return count;
    }

    // Each run is one string, such as "ll".
    private static List<String> split(String text) {
        List<String> out = new ArrayList<>();
        int start = 0;
        for (int end = 1; end <= text.length(); end++) {
            if (end == text.length() || text.charAt(end) != text.charAt(start)) {
                out.add(text.substring(start, end));
                start = end;
            }
        }
        return out;
    }

    // built holds the runs before run i, each at the size chosen for it.
    private static boolean reach(String s, List<String> runs, String built, int i) {
        if (i == runs.size()) {
            return built.equals(s);
        }
        String letter = runs.get(i).substring(0, 1);
        int length = runs.get(i).length();
        int room = s.length() - built.length();
        for (int size = length; size <= room; size++) {
            // A run keeps its size, or grows to three letters or more.
            if (size == length || size >= 3) {
                if (reach(s, runs, built + letter.repeat(size), i + 1)) {
                    return true;
                }
            }
        }
        return false;
    }
}
