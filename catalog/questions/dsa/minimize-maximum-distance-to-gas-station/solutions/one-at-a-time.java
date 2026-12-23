class Solution {
    public double minMaxDistance(int[] positions, int k) {
        int n = positions.length - 1;
        int[] gaps = new int[n];
        int[] parts = new int[n];          // how many equal pieces each gap is cut into
        double[] pieces = new double[n];   // how long those pieces are
        for (int i = 0; i < n; i++) {
            gaps[i] = positions[i + 1] - positions[i];
            parts[i] = 1;
            pieces[i] = gaps[i];
        }
        for (int station = 1; station <= k; station++) {
            // Only a station in the gap with the longest pieces can bring the largest distance down.
            int widest = indexOfLongest(pieces);
            parts[widest]++;
            pieces[widest] = (double) gaps[widest] / parts[widest];
        }
        return pieces[indexOfLongest(pieces)];
    }

    private int indexOfLongest(double[] pieces) {
        int widest = 0;
        for (int i = 1; i < pieces.length; i++) {
            if (pieces[i] > pieces[widest]) widest = i;
        }
        return widest;
    }
}
