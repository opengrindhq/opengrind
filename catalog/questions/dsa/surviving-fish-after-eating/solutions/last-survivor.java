class Solution {
    public int countSurvivors(int[] fishes) {
        int count = 1; // nothing is left of the first fish, so nothing can eat it
        int last = fishes[0]; // the size of the last survivor so far
        for (int i = 1; i < fishes.length; i++) {
            int size = fishes[i];
            if (last > size) continue; // the last survivor eats this fish and stays where it is
            last = size;
            count++;
        }
        return count;
    }
}
