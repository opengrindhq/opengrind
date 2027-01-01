import java.util.ArrayList;
import java.util.List;

class Solution {
    public int calculateWeight(String formula) {
        List<Integer> atoms = new ArrayList<>();
        int i = 0, n = formula.length();
        while (i < n) {
            char letter = formula.charAt(i);
            int weight = letter == 'C' ? 12 : letter == 'H' ? 1 : 16;
            i++;
            int count = 1;
            if (i < n && Character.isDigit(formula.charAt(i))) {
                count = formula.charAt(i) - '0';
                i++;
            }
            for (int k = 0; k < count; k++) {
                atoms.add(weight);
            }
        }
        int total = 0;
        for (int atom : atoms) {
            total += atom;
        }
        return total;
    }
}
