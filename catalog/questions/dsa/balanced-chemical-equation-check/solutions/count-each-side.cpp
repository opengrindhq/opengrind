#include <cctype>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

static vector<string> splitMolecules(const string& side) {
    vector<string> molecules(1);
    for (char c : side) {
        if (c == '+') molecules.push_back("");
        else molecules.back() += c;
    }
    return molecules;
}

// Adds the atoms of every molecule on one side to that side's totals.
static void addSide(const vector<string>& molecules, unordered_map<string, long long>& totals) {
    for (const string& molecule : molecules) {
        size_t i = 0;
        long long coefficient = 0;
        while (i < molecule.size() && isdigit((unsigned char)molecule[i])) {
            coefficient = coefficient * 10 + (molecule[i] - '0');
            i++;
        }
        if (coefficient == 0) coefficient = 1;  // no number in front means one molecule
        while (i < molecule.size()) {
            size_t start = i;
            i++;
            while (i < molecule.size() && islower((unsigned char)molecule[i])) i++;
            string element = molecule.substr(start, i - start);
            long long count = 0;
            while (i < molecule.size() && isdigit((unsigned char)molecule[i])) {
                count = count * 10 + (molecule[i] - '0');
                i++;
            }
            if (count == 0) count = 1;  // no number after the name means one atom
            long long atoms = coefficient * count;
            totals[element] += atoms;
        }
    }
}

class Solution {
public:
    bool isBalanced(string equation) {
        string compact;
        for (char c : equation) if (c != ' ') compact += c;
        size_t eq = compact.find('=');
        vector<string> leftMolecules = splitMolecules(compact.substr(0, eq));
        vector<string> rightMolecules = splitMolecules(compact.substr(eq + 1));
        unordered_map<string, long long> leftTotals, rightTotals;
        addSide(leftMolecules, leftTotals);
        addSide(rightMolecules, rightTotals);
        return leftTotals == rightTotals;
    }
};
