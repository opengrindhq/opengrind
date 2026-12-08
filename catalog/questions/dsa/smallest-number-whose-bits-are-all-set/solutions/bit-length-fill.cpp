class Solution {
public:
    int smallestNumber(int n) {
        int bits = 0;  // how many bits n needs
        while ((n >> bits) > 0) {
            bits++;
        }
        return (1 << bits) - 1;
    }
};
