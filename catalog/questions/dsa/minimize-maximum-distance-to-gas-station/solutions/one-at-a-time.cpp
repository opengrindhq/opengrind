#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    double minMaxDistance(vector<int>& positions, int k) {
        vector<int> gaps;
        for (size_t i = 1; i < positions.size(); i++) gaps.push_back(positions[i] - positions[i - 1]);
        vector<int> parts(gaps.size(), 1);                  // how many equal pieces each gap is cut into
        vector<double> pieces(gaps.begin(), gaps.end());    // how long those pieces are
        for (int station = 1; station <= k; station++) {
            // Only a station in the gap with the longest pieces can bring the largest distance down.
            int widest = max_element(pieces.begin(), pieces.end()) - pieces.begin();
            parts[widest]++;
            pieces[widest] = (double)gaps[widest] / parts[widest];
        }
        return *max_element(pieces.begin(), pieces.end());
    }
};
