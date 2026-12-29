class Solution {
    public double minMaxRatio(int[] soldiers, int tanks) {
        int n = soldiers.length;
        int spares = tanks - n;
        int[] sent = new int[n];          // tanks each battalion has
        double[] ratios = new double[n];  // soldiers per tank in each battalion
        for (int i = 0; i < n; i++) {
            sent[i] = 1;
            ratios[i] = soldiers[i];
        }
        double worst = ratios[indexOfLargest(ratios)];
        for (int spare = 1; spare <= spares; spare++) {
            // Only a tank for the battalion with the largest ratio can bring the largest ratio down.
            int battalion = indexOfLargest(ratios);
            sent[battalion]++;
            ratios[battalion] = (double) soldiers[battalion] / sent[battalion];
            worst = ratios[indexOfLargest(ratios)];
        }
        return worst;
    }

    private int indexOfLargest(double[] ratios) {
        int largest = 0;
        for (int i = 1; i < ratios.length; i++) {
            if (ratios[i] > ratios[largest]) largest = i;
        }
        return largest;
    }
}
