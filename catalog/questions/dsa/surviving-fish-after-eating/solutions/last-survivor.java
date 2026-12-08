class Solution {
    public int countSurvivors(int[] fishes) {
        int count = 1;
        int last = fishes[0];
        for (int i = 1; i < fishes.length; i++) {
            if (last > fishes[i]) continue;
            last = fishes[i];
            count++;
        }
        return count;
    }
}
