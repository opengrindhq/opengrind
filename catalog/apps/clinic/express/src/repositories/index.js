const { createStore } = require('./store');
const { UserRepository } = require('./users');
const { DoctorRepository } = require('./doctors');
const { PatientRepository } = require('./patients');
const { AppointmentRepository } = require('./appointments');
const { InvoiceRepository } = require('./invoices');

/** Every repository over one store. */
function createRepositories(store = createStore()) {
  return {
    store,
    users: new UserRepository(store),
    doctors: new DoctorRepository(store),
    patients: new PatientRepository(store),
    appointments: new AppointmentRepository(store),
    invoices: new InvoiceRepository(store),
  };
}

module.exports = { createRepositories };
