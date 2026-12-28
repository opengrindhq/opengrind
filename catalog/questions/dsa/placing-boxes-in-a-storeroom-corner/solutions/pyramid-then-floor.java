class Solution {
    public int minimumBoxes(int n) {
        // The largest full pile that fits. Each new layer goes underneath, one diagonal wider than the last.
        long layers = 0;
        long bottom = 0; // boxes in the bottom layer
        long held = 0;   // boxes in the whole pile
        long taller = 1; // boxes in a pile one layer taller
        while (taller <= n) {
            layers++;
            bottom += layers;
            held += bottom;
            taller = held + bottom + layers + 1;
        }

        // Spots along the pile's edge: the first takes 1 box, the second 2, the third 3.
        long left = n - held;
        long extra = 0;
        long floor = bottom;
        while (extra + 1 <= left) {
            extra++;
            left -= extra;
            floor++;
        }

        // Too few boxes to fill the next spot, but they still need it.
        if (left > 0) floor++;
        return (int) floor;
    }
}
