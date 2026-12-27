#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    void mergeInPlace(vector<int>& first, vector<int>& second) {
        for (int i = 0; i < (int)first.size(); i++) {
            // The smallest value left is first[i] or the front of second.
            if (first[i] > second[0]) {
                int place = 0;
                swap(first[i], second[0]);
                // Slide the value that came in until second is in order again.
                while (place + 1 < (int)second.size() && second[place] > second[place + 1]) {
                    place++;
                    swap(second[place - 1], second[place]);
                }
            }
        }
    }
};
