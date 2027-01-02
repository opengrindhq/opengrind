#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumWhiteTiles(string floor, int numCarpets, int carpetLen) {
        int n = floor.size();
        // bare[i]: white tiles among the first i tiles, with no carpet down.
        bare.assign(n + 1, 0);
        for (int i = 1; i <= n; i++) bare[i] = bare[i - 1] + (floor[i - 1] == '1');
        this->floor = floor;
        this->carpetLen = carpetLen;
        return fewest(n, numCarpets);
    }

private:
    string floor;
    int carpetLen;
    vector<int> bare;

    // Fewest visible white tiles among the first i tiles, with this many carpets for them.
    int fewest(int i, int carpets) {
        if (carpets * carpetLen >= i) return 0;  // enough carpet to cover them all
        if (carpets == 0) return bare[i];
        int tile = floor[i - 1] == '1' ? 1 : 0;
        int cut = 1;  // no carpet on the last tile
        int leave = fewest(i - cut, carpets) + tile;
        cut = carpetLen;  // a carpet ends on the last tile
        int cover = fewest(i - cut, carpets - 1);
        int result = min(leave, cover);
        return result;
    }
};
