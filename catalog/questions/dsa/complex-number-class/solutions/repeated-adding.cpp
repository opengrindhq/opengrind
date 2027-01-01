#include <cstdlib>
#include <string>
using namespace std;

class ComplexNumber {
    long long real, imag;
public:
    ComplexNumber(int real, int imag) : real(real), imag(imag) {}

    void plus(int real, int imag) {
        this->real += real;
        this->imag += imag;
    }

    void multiply(int real, int imag) {
        long long sumReal = 0;
        long long sumImag = 0;
        // Add one copy of this number for each 1 in the given real part.
        long long copyReal = real < 0 ? -this->real : this->real;
        long long copyImag = real < 0 ? -this->imag : this->imag;
        for (int added = 1; added <= abs(real); added++) {
            sumReal += copyReal;
            sumImag += copyImag;
        }
        // Add one copy times i for each 1 in the given imaginary part.
        long long turnReal = imag < 0 ? this->imag : -this->imag;
        long long turnImag = imag < 0 ? -this->real : this->real;
        for (int turned = 1; turned <= abs(imag); turned++) {
            sumReal += turnReal;
            sumImag += turnImag;
        }
        this->real = sumReal;
        this->imag = sumImag;
    }

    string print() { return to_string(real) + " + i" + to_string(imag); }
};
