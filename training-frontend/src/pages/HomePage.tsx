import React from 'react';
import { Button } from '../components/Wrappers/Button';
import { Input } from '../components/Wrappers/Input';

const HomePage = () => {
return (
  <div style={{ padding: 20 }}>
    <h1>Bem-vindo à Minha Aplicação</h1>
    <Button type="primary">Botão Primário</Button>
    <div style={{ marginTop: 20 }}>
      <Input placeholder="Digite algo..." />
    </div>
  </div>
);
};

export default HomePage;
