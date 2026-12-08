#include <string>
using namespace std;

class Solution {
public:
    int countCharacters(string s) {
        int count = 0;
        for (size_t i = 0; i < s.size(); i++) {
            count++;
        }
        return count;
    }
};
