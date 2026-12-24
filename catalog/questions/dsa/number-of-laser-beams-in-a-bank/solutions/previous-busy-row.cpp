#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfBeams(vector<string>& bank) {
        int total = 0;
        int previous = 0;
        for (const string& row : bank) {
            int count = 0;
            for (char ch : row) {
                if (ch == '1') count++;
            }
            if (count == 0) continue;
            int beams = previous * count;
            total += beams;
            previous = count;
        }
        return total;
    }
};
