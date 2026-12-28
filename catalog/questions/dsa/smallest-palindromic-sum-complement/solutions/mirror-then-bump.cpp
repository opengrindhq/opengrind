#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minPalindromeGap(int x) {
        string bits;
        for (int v = x; v > 0; v /= 2) bits.push_back(v % 2 ? '1' : '0');
        reverse(bits.begin(), bits.end());
        int n = bits.size();
        int half = (n + 1) / 2;  // an odd length counts its middle bit here

        string mirrored = bits;
        for (int i = 0; i < half; i++) {
            int partner = n - 1 - i;
            mirrored[partner] = mirrored[i];
        }
        int total = stoi(mirrored, nullptr, 2);
        if (total > x) return total - x;

        // Add one to the top half, from its last bit leftwards, and keep each partner equal.
        int place = half - 1;
        while (place >= 0 && mirrored[place] == '1') {
            mirrored[place] = mirrored[n - 1 - place] = '0';
            place--;
        }
        if (place < 0) return -1;  // the top half was all ones, so the carry has nowhere to go
        mirrored[place] = mirrored[n - 1 - place] = '1';
        total = stoi(mirrored, nullptr, 2);
        return total - x;
    }
};
