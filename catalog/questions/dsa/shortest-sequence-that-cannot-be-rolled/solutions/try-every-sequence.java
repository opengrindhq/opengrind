class Solution {
    public int shortestMissingSequence(int[] rolls, int k) {
        int length = 1;
        while (true) {
            int[] seq = new int[length];
            Arrays.fill(seq, 1);
            do {
                List<Integer> taken = takeInOrder(rolls, seq);
                if (taken.size() < length) return length;
            } while (nextSequence(seq, k));
            length++;
        }
    }

    // The positions that give seq's faces, each at its first chance. Stops short if a face runs out.
    private List<Integer> takeInOrder(int[] rolls, int[] seq) {
        List<Integer> taken = new ArrayList<>();
        for (int i = 0; i < rolls.length; i++) {
            if (rolls[i] == seq[taken.size()]) {
                taken.add(i);
                if (taken.size() == seq.length) break;
            }
        }
        return taken;
    }

    // Counts seq up by one, like a number whose digits run from 1 to k. False after the last one.
    private boolean nextSequence(int[] seq, int k) {
        for (int place = seq.length - 1; place >= 0; place--) {
            if (seq[place] < k) {
                seq[place]++;
                return true;
            }
            seq[place] = 1;
        }
        return false;
    }
}
