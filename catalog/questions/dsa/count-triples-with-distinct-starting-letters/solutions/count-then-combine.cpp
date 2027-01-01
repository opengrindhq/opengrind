#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long countTriples(vector<string>& strings) {
        string letters = "cakes";
        long long counts[5] = {0, 0, 0, 0, 0};
        for (const string& name : strings) {
            if (name.empty()) continue;
            size_t pos = letters.find(name[0]);
            if (pos != string::npos) counts[pos]++;
        }
        long long total = 0;
        for (int i = 0; i < 5; i++)
            for (int j = i + 1; j < 5; j++)
                for (int k = j + 1; k < 5; k++) {
                    long long ways = counts[i] * counts[j] * counts[k];
                    total += ways;
                }
        return total;
    }
};
