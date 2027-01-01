#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long countTriples(vector<string>& strings) {
        int n = strings.size();
        long long total = 0;
        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++)
                for (int k = j + 1; k < n; k++) {
                    char first = firstOf(strings[i]), second = firstOf(strings[j]), third = firstOf(strings[k]);
                    bool different = first != second && first != third && second != third;
                    bool fits = different && allowed(first) && allowed(second) && allowed(third);
                    if (fits) total++;
                }
        return total;
    }

private:
    // An empty name gives '-', which is not one of the letters.
    char firstOf(const string& name) { return name.empty() ? '-' : name[0]; }

    bool allowed(char c) { return c == 'c' || c == 'a' || c == 'k' || c == 'e' || c == 's'; }
};
