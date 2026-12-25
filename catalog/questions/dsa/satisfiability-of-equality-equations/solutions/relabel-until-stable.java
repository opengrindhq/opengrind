class Solution {
    public boolean equationsPossible(String[] equations) {
        int[] label = new int[26];
        for (int i = 0; i < 26; i++) label[i] = i;
        boolean changed = true;
        while (changed) {
            changed = false;
            for (String eq : equations) {
                if (eq.charAt(1) != '=') continue;
                int x = eq.charAt(0) - 'a', y = eq.charAt(3) - 'a';
                if (label[x] != label[y]) {
                    int newLabel = label[x], oldLabel = label[y];
                    for (int i = 0; i < 26; i++) {
                        if (label[i] == oldLabel) label[i] = newLabel;  // the whole group moves
                    }
                    changed = true;
                }
            }
        }
        for (String eq : equations) {
            if (eq.charAt(1) == '!') {
                int x = eq.charAt(0) - 'a', y = eq.charAt(3) - 'a';
                int labelX = label[x], labelY = label[y];
                if (labelX == labelY) return false;
            }
        }
        return true;
    }
}
