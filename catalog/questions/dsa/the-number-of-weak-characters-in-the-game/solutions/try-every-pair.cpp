#include <vector>
using namespace std;

class Solution {
public:
    int numberOfWeakCharacters(vector<vector<int>>& properties) {
        int weak = 0;
        int n = (int)properties.size();
        for (int i = 0; i < n; i++) {
            int attack = properties[i][0], defense = properties[i][1];
            for (int j = 0; j < n; j++) {
                int otherAttack = properties[j][0], otherDefense = properties[j][1];
                if (otherAttack > attack && otherDefense > defense) {
                    weak++; // one winner is enough, so stop looking
                    break;
                }
            }
        }
        return weak;
    }
};
