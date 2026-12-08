#include <string>
using namespace std;

class Solution {
public:
    int longestDecomposition(string text) {
        int count = 0;
        while (!text.empty()) {
            bool matched = false;
            for (size_t size = 1; size <= text.size() / 2; size++) {
                if (text.compare(0, size, text, text.size() - size, size) == 0) {
                    count += 2;
                    text = text.substr(size, text.size() - 2 * size);
                    matched = true;
                    break;
                }
            }
            if (!matched) {
                return count + 1;
            }
        }
        return count;
    }
};
