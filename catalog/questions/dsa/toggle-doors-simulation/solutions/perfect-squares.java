class Solution {
    public String toggleDoors(int n) {
        // Only the doors numbered 1 * 1, 2 * 2, 3 * 3 and so on end open.
        char[] doors = new char[n];
        Arrays.fill(doors, '0');
        int i = 1;
        int square = 1;
        while (square <= n) {
            doors[square - 1] = '1';
            i++;
            square = i * i;
        }
        return new String(doors);
    }
}
