import java.util.ArrayList;
import java.util.List;

class Solution {
    public int minNumberOfFrogs(String croak_of_frogs) {
        String letters = "croak";
        // progress.get(f) is how many letters of its current call frog f has printed; 0 means it is free.
        List<Integer> progress = new ArrayList<>();
        for (char ch : croak_of_frogs.toCharArray()) {
            int s = letters.indexOf(ch);
            int frog = 0;
            while (frog < progress.size() && progress.get(frog) != s) frog++;
            if (frog == progress.size()) {
                if (s != 0) return -1;
                progress.add(0);
            }
            progress.set(frog, (s + 1) % 5);
        }
        for (int p : progress) {
            if (p != 0) return -1;
        }
        return progress.size();
    }
}
